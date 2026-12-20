import type { RoleCode } from "@/types/chemlens";

export type RouteGuard = {
  allowedRoles: readonly RoleCode[];
  requiredPermission?: string;
  fallback: Partial<Record<RoleCode, string>>;
};

export const routeGuards: readonly (RouteGuard & { prefix: string })[] = [
  {
    prefix: "/",
    allowedRoles: ["Guest", "Student", "Teacher", "Admin"],
    fallback: { Guest: "/", Student: "/", Teacher: "/dashboard", Admin: "/dashboard" },
  },
  {
    prefix: "/lessons",
    allowedRoles: ["Guest", "Student", "Teacher", "Admin"],
    fallback: { Guest: "/lessons", Student: "/lessons", Teacher: "/dashboard", Admin: "/dashboard" },
  },
  {
    prefix: "/entries",
    allowedRoles: ["Guest", "Student", "Teacher", "Admin"],
    fallback: { Guest: "/entries", Student: "/entries", Teacher: "/dashboard", Admin: "/dashboard" },
  },
  {
    prefix: "/quizzes",
    allowedRoles: ["Guest", "Student", "Teacher", "Admin"],
    fallback: { Guest: "/quizzes", Student: "/quizzes", Teacher: "/dashboard", Admin: "/dashboard" },
  },
  {
    prefix: "/me/progress",
    allowedRoles: ["Student"],
    fallback: { Guest: "/not-found-mask", Student: "/me/progress", Teacher: "/not-found-mask", Admin: "/not-found-mask" },
  },
  {
    prefix: "/admin",
    allowedRoles: ["Admin"],
    requiredPermission: "permissions.manage",
    fallback: { Guest: "/not-found-mask", Student: "/not-found-mask", Teacher: "/not-found-mask", Admin: "/dashboard" },
  },
  {
    prefix: "/dashboard",
    allowedRoles: ["Teacher", "Admin"],
    fallback: { Guest: "/not-found-mask", Student: "/not-found-mask", Teacher: "/dashboard", Admin: "/dashboard" },
  },
] as const;

export function findRouteGuard(pathname: string) {
  return [...routeGuards]
    .sort((a, b) => b.prefix.length - a.prefix.length)
    .find(({ prefix }) => pathname === prefix || pathname.startsWith(`${prefix}/`));
}

export function defaultLanding(role: RoleCode) {
  if (role === "Teacher" || role === "Admin") return "/dashboard";
  if (role === "Student") return "/me/progress";
  return "/";
}
