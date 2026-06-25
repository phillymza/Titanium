import { eLayoutType, RoutesService } from '@abp/ng.core';
import {
  EnvironmentProviders,
  inject,
  makeEnvironmentProviders,
  provideAppInitializer,
} from '@angular/core';
import { eFrameworkRouteNames } from '../enums/route-names';

export const FRAMEWORK_ROUTE_PROVIDERS = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];

export function configureRoutes() {
  const routesService = inject(RoutesService);
  routesService.add([
    {
      path: '/framework',
      name: eFrameworkRouteNames.Framework,
      iconClass: 'fas fa-book',
      layout: eLayoutType.application,
      order: 3,
    },
  ]);
}

const FRAMEWORK_PROVIDERS: EnvironmentProviders[] = [...FRAMEWORK_ROUTE_PROVIDERS];

export function provideFramework() {
  return makeEnvironmentProviders(FRAMEWORK_PROVIDERS);
}
