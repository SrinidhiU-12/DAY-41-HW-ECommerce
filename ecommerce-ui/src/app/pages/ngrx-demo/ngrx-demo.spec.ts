
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideMockStore } from '@ngrx/store/testing';

import { NgrxDemo } from './ngrx-demo';

describe('NgrxDemo', () => {
  let component: NgrxDemo;
  let fixture: ComponentFixture<NgrxDemo>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NgrxDemo],
      providers: [
        provideMockStore({
          initialState: {
            inventoryDemo: {
              inventory: [],
              loading: false,
              error: null
            }
          }
        })
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(NgrxDemo);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
