import { Routes } from '@angular/router';
import { MeetingListPageComponent } from './features/meetings/pages/meeting-list-page/meeting-list-page';
import { MeetingCreatePageComponent } from './features/meetings/pages/meeting-create-page/meeting-create-page';
import { MeetingDetailsPageComponent } from './features/meetings/pages/meeting-details-page/meeting-details-page';

export const routes: Routes = [
  { path: '', redirectTo: 'meetings', pathMatch: 'full' },
  { path: 'meetings', component: MeetingListPageComponent },
  { path: 'meetings/create', component: MeetingCreatePageComponent },
  { path: 'meetings/:id', component: MeetingDetailsPageComponent }
];