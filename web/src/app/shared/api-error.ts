import { HttpErrorResponse } from '@angular/common/http';

/** Turns an API error into a message that can be shown on screen. */
export function getErrorMessage(error: HttpErrorResponse): string {
  // Status 0: the browser never got a response
  if (error.status === 0) return 'Could not connect to the server.';

  // Results.BadRequest("...") and Results.Conflict("...") send plain text
  if (typeof error.error === 'string') return error.error;

  // Automatic validation sends { errors: { Name: ["..."] } }
  const messages = Object.values<string[]>(error.error?.errors ?? {}).flat();
  return messages[0] ?? 'Something went wrong. Please try again.';
}
