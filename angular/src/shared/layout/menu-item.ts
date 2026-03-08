export class MenuItem {
    id: number;
    parentId: number;
    label: string;
    route: string;
    parameters: {};
    icon: string;
    permissionName: string;
    isActive?: boolean;
    isCollapsed?: boolean;
    children: MenuItem[];
    hasBadge: boolean;
    badgeValue: number;

    constructor(
        label: string,
        route: string,
        parameters?: Object,
        icon?: string,
        permissionName: string = null,
        children: MenuItem[] = null,
        hasBadge = false,
        badgeValue = 0,
    ) {
        this.label = label;
        this.route = route;
        this.parameters = parameters;
        this.icon = icon;
        this.permissionName = permissionName;
        this.children = children;
        this.hasBadge = hasBadge;
        this.badgeValue = badgeValue;
    }

    updateBadgeValue(value) {
        this.badgeValue = value;
    }
}
