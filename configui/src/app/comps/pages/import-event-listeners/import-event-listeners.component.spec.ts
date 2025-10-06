import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ImportEventListenersComponent } from './import-event-listeners.component';

describe('ImportEventListenersComponent', () => {
  let component: ImportEventListenersComponent;
  let fixture: ComponentFixture<ImportEventListenersComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ImportEventListenersComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ImportEventListenersComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
