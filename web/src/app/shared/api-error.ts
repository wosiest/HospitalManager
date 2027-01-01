import { HttpErrorResponse } from '@angular/common/http';
import { Message } from '../i18n/message';

/** Turns an API error into a message that can be shown on screen. */
export function getErrorMessage(error: HttpErrorResponse): Message {
  // Status 0: the browser never got a response
  if (error.status === 0) return { key: 'common.errorConnection' };

  // Results.BadRequest("...") and Results.Conflict("...") send plain text
  if (typeof error.error === 'string') return error.error;

  // Automatic validation sends { errors: { Name: ["..."] } }
  const messages = Object.values<string[]>(error.error?.errors ?? {}).flat();
  return messages[0] ?? { key: 'common.errorUnknown' };
}
