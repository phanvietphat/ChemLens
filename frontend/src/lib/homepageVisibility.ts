export type HomepageSection =
  | "dashboardCrud"
  | "batchProvisioning"
  | "analyticsCards"
  | "permissionWidgets";

const dashboardOnlyHomepageSections: Record<HomepageSection, boolean> = {
  dashboardCrud: false,
  batchProvisioning: false,
  analyticsCards: false,
  permissionWidgets: false,
};

export function showHomepageSection(section: HomepageSection): boolean {
  return dashboardOnlyHomepageSections[section] ?? false;
}
