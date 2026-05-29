import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MeetingService } from '../../../../core/services/meeting';
import { Meeting } from '../../../../core/models/meeting.model';

@Component({
  selector: 'app-meeting-list-page',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './meeting-list-page.html'
})
export class MeetingListPageComponent implements OnInit {
  private meetingService = inject(MeetingService);
  private cdr = inject(ChangeDetectorRef);

  meetings: Meeting[] = [];

  ngOnInit(): void {
    this.meetingService.getAll().subscribe({
      next: (data) => {
        console.log('Meetings:', data);
        this.meetings = data;
        this.cdr.detectChanges();
      },
      error: (err) => console.error(err)
    });
  }
}