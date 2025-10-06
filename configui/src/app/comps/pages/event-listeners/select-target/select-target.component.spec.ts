import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SelectTargetComponent } from './select-target.component';

describe('SelectTargetComponent', () => {
  let component: SelectTargetComponent;
  let fixture: ComponentFixture<SelectTargetComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SelectTargetComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(SelectTargetComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
