import { TestBed } from '@angular/core/testing';
import { SnackbarService } from './snackbar.service';

describe('SnackbarService', () => {
  let service: SnackbarService;

  beforeEach(() => {
    vi.useFakeTimers();
    TestBed.configureTestingModule({
      providers: [SnackbarService]
    });
    service = TestBed.inject(SnackbarService);
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('shows a message and dismisses it automatically', () => {
    service.show('Request failed.', 'error');

    expect(service.visible()).toBe(true);
    expect(service.message()).toBe('Request failed.');

    vi.advanceTimersByTime(5000);

    expect(service.visible()).toBe(false);
    expect(service.message()).toBe('');
  });

  it('replaces an existing message when shown again', () => {
    service.show('First error.', 'error');
    service.show('Second error.', 'error');

    expect(service.visible()).toBe(true);
    expect(service.message()).toBe('Second error.');

    vi.advanceTimersByTime(4999);
    expect(service.visible()).toBe(true);

    vi.advanceTimersByTime(1);
    expect(service.visible()).toBe(false);
  });
});
