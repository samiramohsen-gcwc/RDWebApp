///<reference path="../node_modules/app-web-resources/App/Framework/scripts/app.d.ts"/>
///<reference path="../node_modules/app-web-resources/App/Framework/scripts/libs/app.signalr.d.ts"/>
///<reference path="../node_modules/moment/moment.d.ts"/>

// Typings reference file, see links for more information
// https://github.com/typings/typings
// https://www.typescriptlang.org/docs/handbook/writing-declaration-files.html

declare var Dynamsoft: any;
declare var Push: any;
declare var KTMenu: any; // Related to Metronic
declare var KTToggle: any; // Related to Metronic
declare var KTUtil: any; // Related to Metronic
declare var SmoothScroll: any;
declare var KTCookie: any;
declare var bootstrap: any;

declare namespace app {
  namespace ui {
    function setBusy(elm?: any, text?: any, optionsOrPromise?: any): void;
  }
}

/**
 * rtl-detect
 */

declare module 'rtl-detect';


/**
 * enable the import from the .json files
 */

declare module '*.json' {
  const value: any;
  export default value;
}
