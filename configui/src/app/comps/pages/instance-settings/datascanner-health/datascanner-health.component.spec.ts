import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DatascannerHealthComponent } from './datascanner-health.component';

describe('DatascannerHealthComponent', () => {
  let component: DatascannerHealthComponent;
  let fixture: ComponentFixture<DatascannerHealthComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DatascannerHealthComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(DatascannerHealthComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
