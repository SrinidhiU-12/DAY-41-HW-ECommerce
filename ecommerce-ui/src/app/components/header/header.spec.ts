
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Header } from './header';

describe('Header', () => {
  let component: Header;
  let fixture: ComponentFixture<Header>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Header]
    }).compileComponents();

    fixture = TestBed.createComponent(Header);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the header component', () => {
    expect(component).toBeTruthy();
  });

  it('should display the NexaMart brand name', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('NexaMart');
  });

  it('should display the announcement message', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Welcome');
  });

  it('should display the brand message', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('shopping');
  });
});
