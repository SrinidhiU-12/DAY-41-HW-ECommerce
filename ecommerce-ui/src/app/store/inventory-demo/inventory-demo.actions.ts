import { createAction, props } from '@ngrx/store';
import { Inventory } from '../../models/inventory';

export const loadInventory = createAction(
  '[Inventory Demo] Load Inventory'
);

export const loadInventorySuccess = createAction(
  '[Inventory Demo] Load Inventory Success',
  props<{ inventory: Inventory[] }>()
);

export const loadInventoryFailure = createAction(
  '[Inventory Demo] Load Inventory Failure',
  props<{ error: string }>()
);