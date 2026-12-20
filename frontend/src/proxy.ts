import { NextResponse } from "next/server";
import type { NextRequest } from "next/server";
import type { RoleCode } from "@/types/chemlens";

const protectedPrefixes = ["/dashboard", "/admin", "/me/progress"];
const authCookie = "chemlens_auth_context";

function decodeContext(value: string | undefined): { role?: RoleCode; permissions?: string[] } | null {
  if (!value) return null;
  try {
    const binary = atob(value);
    const bytes = Uint8Array.from(binary, (character) => character.charCodeAt(0));
    const json = new TextDecoder().decode(bytes);
    return JSON.parse(json) as {
      role?: RoleCode;
      permissions?: string[];
    };
  } catch {
    return null;
  }
}

export function proxy(request: NextRequest) {
  const { pathname } = request.nextUrl;
  if (
    pathname === "/login" ||
    pathname.startsWith("/auth") ||
    pathname.startsWith("/_next") ||
    pathname.startsWith("/api") ||
    pathname.startsWith("/favicon")
  ) {
    return NextResponse.next();
  }

  if (pathname === "/teaching" || pathname.startsWith("/teaching/")) {
    return NextResponse.rewrite(new URL("/not-found-mask", request.url));
  }

  if (!protectedPrefixes.some((prefix) => pathname === prefix || pathname.startsWith(`${prefix}/`))) {
    return NextResponse.next();
  }

  const context = decodeContext(request.cookies.get(authCookie)?.value);
  if (!context?.role) {
    return NextResponse.rewrite(new URL("/not-found-mask", request.url));
  }

  const role = context.role;
  if (pathname.startsWith("/dashboard") && role !== "Teacher" && role !== "Admin") {
    return NextResponse.rewrite(new URL("/not-found-mask", request.url));
  }

  if (
    pathname.startsWith("/dashboard/roles") &&
    !context.permissions?.includes("permissions.manage")
  ) {
    return NextResponse.rewrite(new URL("/not-found-mask", request.url));
  }

  if (
    pathname.startsWith("/dashboard/users") &&
    !context.permissions?.includes("users.manage_staff")
  ) {
    return NextResponse.rewrite(new URL("/not-found-mask", request.url));
  }

  if (
    pathname.startsWith("/dashboard/lessons") ||
    pathname.startsWith("/dashboard/topics") ||
    pathname.startsWith("/dashboard/entries") ||
    pathname.startsWith("/dashboard/entry-types") ||
    pathname.startsWith("/dashboard/quizzes")
  ) {
    if (!context.permissions?.includes("content.write") && role !== "Admin") {
      return NextResponse.rewrite(new URL("/not-found-mask", request.url));
    }
  }

  if (pathname.startsWith("/admin")) {
    if (role !== "Admin" || !context.permissions?.includes("permissions.manage")) {
      return NextResponse.rewrite(new URL("/not-found-mask", request.url));
    }
  }

  if (pathname.startsWith("/me/progress") && role !== "Student") {
    return NextResponse.rewrite(new URL("/not-found-mask", request.url));
  }

  return NextResponse.next();
}

export const config = {
  matcher: ["/teaching", "/teaching/:path*", "/dashboard/:path*", "/admin/:path*", "/me/progress/:path*"],
};
