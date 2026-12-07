
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Home } from './home';

describe('Home', () => {
  let component: Home;
  let fixture: ComponentFixture<Home>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Home]
    }).compileComponents();

    fixture = TestBed.createComponent(Home);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the home component', () => {
    expect(component).toBeTruthy();
  });

  it('should display the welcome heading', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Discover More.');
    expect(element.textContent).toContain('Shop Smarter.');
  });

  it('should display the featured product name', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Wireless Headphones');
  });

  it('should display the product price', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('2,499');
  });

  it('should update the customer name using two-way binding', async () => {
    const element: HTMLInputElement =
      fixture.nativeElement.querySelector('#customerName');

    element.value = 'Srinidhi';
    element.dispatchEvent(new Event('input'));

    fixture.detectChanges();
    await fixture.whenStable();

    expect(component.customerName).toBe('Srinidhi');
    expect(fixture.nativeElement.textContent)
      .toContain('Hello, Srinidhi!');
  });

  it('should call the Add to Cart handler with the product name', () => {
    const handler = vi.spyOn(component, 'handleAddToCart');

    component.handleAddToCart('Wireless Headphones');

    expect(handler).toHaveBeenCalledWith('Wireless Headphones');
  });

  it('should scroll to the featured products when Shop Now is clicked', () => {
    const featuredSection = fixture.nativeElement.querySelector(
      '#featured-products'
    );

    const scrollSpy = vi.spyOn(featuredSection, 'scrollIntoView');

    component.shopNow();

    expect(scrollSpy).toHaveBeenCalledWith({
      behavior: 'smooth'
    });
  });
});
