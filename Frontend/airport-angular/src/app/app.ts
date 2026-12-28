import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CITIES, LuggageItem, STATUSES } from './models/luggage.model';
import { LuggageService } from './services/luggage.service';

@Component({
  imports: [CommonModule, FormsModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit {
  private readonly luggageService = inject(LuggageService);

  protected readonly cities = CITIES;
  protected readonly statuses = STATUSES;

  protected readonly items = signal<LuggageItem[]>([]);
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly success = signal<string | null>(null);
  protected readonly searchTerm = signal('');
  protected readonly statusFilter = signal('All');
  protected readonly isEditing = signal(false);

  protected form: LuggageItem = this.createEmptyForm();

  protected readonly totalCount = computed(() => this.items().length);
  protected readonly inTransitCount = computed(
    () => this.items().filter((x) => x.status === 'In-Transit').length,
  );
  protected readonly lostCount = computed(
    () => this.items().filter((x) => x.status === 'Lost').length,
  );
  protected readonly deliveredCount = computed(
    () => this.items().filter((x) => x.status === 'Delivered').length,
  );

  protected readonly filteredItems = computed(() => {
    const status = this.statusFilter();
    const term = this.searchTerm().trim().toLowerCase();

    return this.items().filter((item) => {
      const matchesStatus = status === 'All' || item.status === status;
      const matchesSearch =
        !term ||
        item.luggageId.toString().includes(term) ||
        item.tagNumber.toLowerCase().includes(term) ||
        item.passengerName.toLowerCase().includes(term) ||
        item.flightNo.toLowerCase().includes(term) ||
        item.sourcePlace.toLowerCase().includes(term) ||
        item.destination.toLowerCase().includes(term);

      return matchesStatus && matchesSearch;
    });
  });

  ngOnInit(): void {
    this.loadItems();
  }

  protected loadItems(): void {
    this.loading.set(true);
    this.error.set(null);

    this.luggageService.getAll().subscribe({
      next: (data) => {
        this.items.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(
          'Could not connect to AirportAPI at http://localhost:5300. Make sure the backend is running.',
        );
        this.loading.set(false);
      },
    });
  }

  protected submitForm(): void {
    this.error.set(null);
    this.success.set(null);

    const validationError = this.validateForm();
    if (validationError) {
      this.error.set(validationError);
      return;
    }

    const payload: LuggageItem = {
      ...this.form,
      luggageId: Number(this.form.luggageId),
      tagNumber: this.form.tagNumber.trim().toUpperCase(),
      passengerName: this.form.passengerName.trim(),
      flightNo: this.form.flightNo.trim().toUpperCase(),
      weightKg: Number(this.form.weightKg),
      email: this.form.email.trim(),
    };

    if (this.isEditing()) {
      this.luggageService.update(payload.luggageId, payload).subscribe({
        next: (updated) => {
          this.items.update((list) =>
            list.map((item) => (item.luggageId === updated.luggageId ? updated : item)),
          );
          this.success.set(`Luggage ${updated.tagNumber} updated successfully.`);
          this.resetForm();
        },
        error: (err: HttpErrorResponse) => {
          this.error.set(err.error?.message || 'Failed to update luggage record.');
        },
      });
    } else {
      this.luggageService.add(payload).subscribe({
        next: (created) => {
          this.items.update((list) =>
            [...list, created].sort((a, b) => a.luggageId - b.luggageId),
          );
          this.success.set(`Luggage ${created.tagNumber} added successfully.`);
          this.resetForm();
        },
        error: (err: HttpErrorResponse) => {
          this.error.set(err.error?.message || 'Failed to add luggage record.');
        },
      });
    }
  }

  protected editItem(item: LuggageItem): void {
    this.error.set(null);
    this.success.set(null);
    this.isEditing.set(true);
    this.form = {
      ...item,
      addedDate: item.addedDate.slice(0, 10),
    };
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  protected deleteItem(item: LuggageItem): void {
    this.error.set(null);
    this.success.set(null);

    if (!window.confirm(`Delete luggage ${item.tagNumber} (${item.passengerName})?`)) {
      return;
    }

    this.luggageService.delete(item.luggageId).subscribe({
      next: () => {
        this.items.update((list) => list.filter((x) => x.luggageId !== item.luggageId));
        this.success.set(`Luggage ${item.tagNumber} deleted successfully.`);
        if (this.isEditing() && this.form.luggageId === item.luggageId) {
          this.resetForm();
        }
      },
      error: (err: HttpErrorResponse) => {
        this.error.set(err.error?.message || 'Failed to delete luggage record.');
      },
    });
  }

  protected resetForm(): void {
    this.isEditing.set(false);
    this.form = this.createEmptyForm();
  }

  protected statusClass(status: string): string {
    return status.toLowerCase().replace(/\s+/g, '-');
  }

  private validateForm(): string | null {
    if (!this.form.luggageId || this.form.luggageId <= 0) {
      return 'LuggageId must be a positive number.';
    }
    if (!/^TAG-\d{3}$/i.test(this.form.tagNumber.trim())) {
      return 'TagNumber must match TAG-101 format.';
    }
    if (!/^[a-zA-Z ]{3,30}$/.test(this.form.passengerName.trim())) {
      return 'PassengerName must contain only alphabets (3-30 characters).';
    }
    if (!/^(AI|6E|UK|SG)-\d{3}$/i.test(this.form.flightNo.trim())) {
      return 'FlightNo must match AI-202, 6E-405, UK-811, or SG-101 format.';
    }
    if (this.form.sourcePlace === this.form.destination) {
      return 'Destination cannot be the same as SourcePlace.';
    }
    if (!this.form.weightKg || this.form.weightKg <= 0 || this.form.weightKg > 50) {
      return 'WeightKg must be between 0.1 and 50.';
    }
    if (!/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(this.form.email.trim())) {
      return 'Email must be in a valid format like abc@gmail.com.';
    }
    if (!this.form.addedDate) {
      return 'AddedDate is required.';
    }
    return null;
  }

  private createEmptyForm(): LuggageItem {
    const today = new Date().toISOString().slice(0, 10);
    return {
      luggageId: 0,
      tagNumber: '',
      passengerName: '',
      flightNo: '',
      sourcePlace: 'Bangalore',
      destination: 'Delhi',
      weightKg: 10,
      status: 'Checked-In',
      email: '',
      addedDate: today,
    };
  }
}
