import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MeetingDetailsPageComponent } from './meeting-details-page';

describe('MeetingDetailsPage', () => {
  let component: MeetingDetailsPageComponent;
  let fixture: ComponentFixture<MeetingDetailsPageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MeetingDetailsPageComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(MeetingDetailsPageComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
