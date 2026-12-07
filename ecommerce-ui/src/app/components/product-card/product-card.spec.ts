
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductCard } from './product-card';

describe('ProductCard', () => {
  let component: ProductCard;
  let fixture: ComponentFixture<ProductCard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductCard]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductCard);
    component = fixture.componentInstance;

    component.productName = 'Wireless Headphones';
    component.productPrice = 2499;

    fixture.detectChanges();
  });

  it('should create the product card component', () => {
    expect(component).toBeTruthy();
  });

  it('should display the product name', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Wireless Headphones');
  });

  it('should display the product price', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('2,499');
  });

  it('should receive product name through Input', () => {
    expect(component.productName).toBe('Wireless Headphones');
  });

  it('should receive product price through Input', () => {
    expect(component.productPrice).toBe(2499);
  });

  it('should emit the product name through Output', () => {
    const emitSpy = vi.spyOn(component.addToCart, 'emit');

    component.onAddToCart();

    expect(emitSpy).toHaveBeenCalledWith('Wireless Headphones');
  });

  it('should call onAddToCart when the button is clicked', () => {
    const emitSpy = vi.spyOn(component.addToCart, 'emit');

    const button: HTMLButtonElement =
      fixture.nativeElement.querySelector('.add-to-cart-button');

    button.click();

    expect(emitSpy).toHaveBeenCalledWith('Wireless Headphones');
  });
});
