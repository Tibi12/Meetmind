export interface TranscriptEntry {
  id: number;
  speakerName: string;
  content: string;
  sequenceNumber: number;
}

export interface Meeting {
  id: number;
  title: string;
  rawTranscript: string;
  createdAtUtc: string;
  transcriptEntries: TranscriptEntry[];
}

export interface CreateMeetingRequest {
  title: string;
  rawTranscript: string;
}