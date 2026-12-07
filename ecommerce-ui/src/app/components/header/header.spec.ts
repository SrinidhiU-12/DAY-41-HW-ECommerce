
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Header } from './header';

describe('Header', () => {
  let component: Header;
  let fixture: ComponentFixture<Header>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Header],
      providers: [provideRouter([])]
    }).compileComponents();

    fixture = TestBed.createComponent(Header);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the header component', () => {
    expect(component).toBeTruthy();
  });

  it('should display the NexaMart brand name', () => {
    expect(fixture.nativeElement.textContent).toContain('Nexa');
    expect(fixture.nativeElement.textContent).toContain('Mart');
  });

  it('should display the announcement message', () => {
    expect(fixture.nativeElement.textContent)
      .toContain('Discover something new');
  });

  it('should display the brand message', () => {
    expect(fixture.nativeElement.textContent)
      .toContain('Shopping made simple');
  });
});
