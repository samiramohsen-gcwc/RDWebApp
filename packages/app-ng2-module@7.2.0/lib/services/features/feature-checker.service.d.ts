/// <reference types="app-web-resources" />
import * as i0 from "@angular/core";
export declare class FeatureCheckerService {
    get(featureName: string): app.features.IFeature;
    getValue(featureName: string): string;
    isEnabled(featureName: string): boolean;
    static ɵfac: i0.ɵɵFactoryDeclaration<FeatureCheckerService, never>;
    static ɵprov: i0.ɵɵInjectableDeclaration<FeatureCheckerService>;
}
