// // // import {
// // //   ApplicationConfig,
// // //   provideBrowserGlobalErrorListeners
// // // } from '@angular/core';

// // // import { provideRouter } from '@angular/router';
// // // import { provideHttpClient } from '@angular/common/http';

// // // import { routes } from './app.routes';

// // // export const appConfig: ApplicationConfig = {
// // //   providers: [
// // //     provideBrowserGlobalErrorListeners(),
// // //     provideRouter(routes),
// // //     provideHttpClient()
// // //   ]
// // // };

// // import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';

// // import { provideRouter } from '@angular/router';

// // import { provideHttpClient, withInterceptors } from '@angular/common/http';

// // import { routes } from './app.routes';
// // import { authInterceptor } from './interceptors/auth-interceptor';
// // import { provideStore } from '@ngrx/store';

// // export const appConfig: ApplicationConfig = {
// //   providers: [
// //     provideBrowserGlobalErrorListeners(),
// //     provideRouter(routes),
// //     provideHttpClient(withInterceptors([authInterceptor])),
// //     provideStore(),
// //   ],
// // }; 


// import {
//   ApplicationConfig,
//   provideBrowserGlobalErrorListeners
// } from '@angular/core';

// import { provideRouter } from '@angular/router';
// import {
//   provideHttpClient,
//   withInterceptors
// } from '@angular/common/http';

// import { provideStore } from '@ngrx/store';

// import { routes } from './app.routes';
// import { authInterceptor } from './interceptors/auth-interceptor';

// import {
//   inventoryDemoReducer
// } from './store/inventory-demo/inventory-demo.reducer';

// export const appConfig: ApplicationConfig = {
//   providers: [
//     provideBrowserGlobalErrorListeners(),
//     provideRouter(routes),
//     provideHttpClient(withInterceptors([authInterceptor])),
//     provideStore({
//       inventoryDemo: inventoryDemoReducer
//     })
//   ],
// }; 



import {
  ApplicationConfig,
  provideBrowserGlobalErrorListeners
} from '@angular/core';

import { provideRouter } from '@angular/router';
import {
  provideHttpClient,
  withInterceptors
} from '@angular/common/http';

import { provideStore } from '@ngrx/store';
import { provideEffects } from '@ngrx/effects';

import { routes } from './app.routes';
import { authInterceptor } from './interceptors/auth-interceptor';

import {
  inventoryDemoReducer
} from './store/inventory-demo/inventory-demo.reducer';

import {
  InventoryDemoEffects
} from './store/inventory-demo/inventory-demo.effects';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideHttpClient(withInterceptors([authInterceptor])),

    provideStore({
      inventoryDemo: inventoryDemoReducer
    }),

    provideEffects([InventoryDemoEffects])
  ],
};


