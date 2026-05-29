import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { MeetingService } from '../../../../core/services/meeting';

@Component({
  selector: 'app-meeting-create-page',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './meeting-create-page.html'
})
export class MeetingCreatePageComponent {
  private meetingService = inject(MeetingService);
  private router = inject(Router);

  title = '';
  rawTranscript = '';

  submit(): void {
    if (!this.title || !this.rawTranscript) return;

    this.meetingService.create({
      title: this.title,
      rawTranscript: this.rawTranscript
    }).subscribe({
      next: () => {
        this.router.navigate(['/meetings']);
      },
      error: (err) => {
        console.error('Create failed:', err);
      }
    });
  }
}