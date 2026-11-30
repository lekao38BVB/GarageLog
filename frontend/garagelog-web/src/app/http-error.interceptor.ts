import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { SnackbarService } from './services/snackbar.service';

export const httpErrorInterceptor: HttpInterceptorFn = (request, next) => {
  const snackbar = inject(SnackbarService);

  return next(request).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse) {
        snackbar.show(getErrorMessage(error), 'error');
      }

      return throwError(() => error);
    })
  );
};

function getErrorMessage(error: HttpErrorResponse): string {
  if (isMessagePayload(error.error)) {
    return error.error.message;
  }

  if (typeof error.error === 'string' && error.error.trim()) {
    return error.error;
  }

  return 'Something went wrong. Please try again.';
}

function isMessagePayload(value: unknown): value is { message: string } {
  return typeof value === 'object'
    && value !== null
    && 'message' in value
    && typeof value.message === 'string'
    && value.message.trim().length > 0;
}
