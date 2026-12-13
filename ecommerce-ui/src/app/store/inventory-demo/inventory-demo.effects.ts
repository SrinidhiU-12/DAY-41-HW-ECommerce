
import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { catchError, map, mergeMap, of } from 'rxjs';

import { InventoryService } from '../../services/inventory';

import {
  loadInventory,
  loadInventorySuccess,
  loadInventoryFailure
} from './inventory-demo.actions';

@Injectable()
export class InventoryDemoEffects {
  private readonly actions$ = inject(Actions);
  private readonly inventoryService = inject(InventoryService);

  loadInventory$ = createEffect(() =>
    this.actions$.pipe(
      ofType(loadInventory),
      mergeMap(() =>
        this.inventoryService.getInventory().pipe(
          map(inventory => loadInventorySuccess({ inventory })),
          catchError(() =>
            of(loadInventoryFailure({
              error: 'Unable to load inventory.'
            }))
          )
        )
      )
    )
  );
}
