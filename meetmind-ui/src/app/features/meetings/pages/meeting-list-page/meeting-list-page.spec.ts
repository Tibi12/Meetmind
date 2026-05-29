import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MeetingListPageComponent } from './meeting-list-page';

describe('MeetingListPage', () => {
  let component: MeetingListPageComponent;
  let fixture: ComponentFixture<MeetingListPageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MeetingListPageComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(MeetingListPageComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
