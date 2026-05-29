import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MeetingService } from '../../../../core/services/meeting';
import { Meeting } from '../../../../core/models/meeting.model';

@Component({
  selector: 'app-meeting-details-page',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './meeting-details-page.html'
})
export class MeetingDetailsPageComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private meetingService = inject(MeetingService);
  private cdr = inject(ChangeDetectorRef);

  meeting: Meeting | null = null;

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.meetingService.getById(id).subscribe({
      next: (data) => {
        console.log('Meeting details:', data);
        this.meeting = data;
        this.cdr.detectChanges();
      },
      error: (err) => console.error(err)
    });
  }
}