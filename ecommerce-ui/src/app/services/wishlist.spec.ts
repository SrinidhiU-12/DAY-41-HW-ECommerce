// import { TestBed } from '@angular/core/testing';
// import { Wishlist } from './wishlist';

// describe('Wishlist', () => {
//   let service: Wishlist;

//   beforeEach(() => {
//     TestBed.configureTestingModule({});
//     service = TestBed.inject(Wishlist);
//   });

//   it('should be created', () => {
//     expect(service).toBeTruthy();
//   });
// });


import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { WishlistService } from './wishlist';

describe('WishlistService', () => {
  let service: WishlistService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient()]
    });

    service = TestBed.inject(WishlistService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});

