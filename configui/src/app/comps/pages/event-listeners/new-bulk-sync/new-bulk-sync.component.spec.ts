import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NewBulkSyncComponent } from './new-bulk-sync.component';

describe('NewBulkSyncComponent', () => {
  let component: NewBulkSyncComponent;
  let fixture: ComponentFixture<NewBulkSyncComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NewBulkSyncComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(NewBulkSyncComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
