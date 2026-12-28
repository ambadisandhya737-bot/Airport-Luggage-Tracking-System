import { CommonModule } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TodoFilter, TodoItem, TodoPriority } from './models/todo.model';
import { TodoService } from './services/todo.service';

@Component({
  imports: [CommonModule, FormsModule],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit {
  private readonly todoService = inject(TodoService);

  protected readonly todos = signal<TodoItem[]>([]);
  protected readonly filter = signal<TodoFilter>('all');
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);

  // Add form fields
  protected newTitle = '';
  protected newDescription = '';
  protected newPriority: TodoPriority = 'medium';

  // Inline edit state
  protected readonly editingId = signal<number | null>(null);
  protected editTitle = '';
  protected editDescription = '';
  protected editPriority: TodoPriority = 'medium';

  protected readonly totalCount = computed(() => this.todos().length);
  protected readonly activeCount = computed(
    () => this.todos().filter((t) => !t.isCompleted).length,
  );
  protected readonly completedCount = computed(
    () => this.todos().filter((t) => t.isCompleted).length,
  );

  protected readonly filteredTodos = computed(() => {
    const currentFilter = this.filter();
    const list = this.todos();
    if (currentFilter === 'active') return list.filter((t) => !t.isCompleted);
    if (currentFilter === 'completed') return list.filter((t) => t.isCompleted);
    return list;
  });

  ngOnInit(): void {
    this.loadTodos();
  }

  protected loadTodos(): void {
    this.loading.set(true);
    this.error.set(null);

    this.todoService.getAll().subscribe({
      next: (items) => {
        this.todos.set(items);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(
          'Could not connect to the backend API at http://localhost:5200. Make sure TodoAPI is running.',
        );
        this.loading.set(false);
      },
    });
  }

  protected setFilter(next: TodoFilter): void {
    this.filter.set(next);
  }

  protected addTodo(): void {
    const title = this.newTitle.trim();
    if (!title) return;

    this.error.set(null);
    this.todoService
      .create({
        title,
        description: this.newDescription.trim() || undefined,
        priority: this.newPriority,
      })
      .subscribe({
        next: (created) => {
          this.todos.update((items) => [created, ...items]);
          this.newTitle = '';
          this.newDescription = '';
          this.newPriority = 'medium';
        },
        error: () => {
          this.error.set('Failed to add task. Please check that the API is running.');
        },
      });
  }

  protected toggleTodo(todo: TodoItem): void {
    this.error.set(null);
    this.todoService.toggle(todo.id).subscribe({
      next: (updated) => {
        this.todos.update((items) =>
          items.map((item) => (item.id === updated.id ? updated : item)),
        );
      },
      error: () => {
        this.error.set('Failed to update task status.');
      },
    });
  }

  protected startEdit(todo: TodoItem): void {
    this.editingId.set(todo.id);
    this.editTitle = todo.title;
    this.editDescription = todo.description ?? '';
    this.editPriority = todo.priority;
  }

  protected cancelEdit(): void {
    this.editingId.set(null);
  }

  protected saveEdit(todo: TodoItem): void {
    const title = this.editTitle.trim();
    if (!title) return;

    this.error.set(null);
    this.todoService
      .update(todo.id, {
        title,
        description: this.editDescription.trim(),
        priority: this.editPriority,
      })
      .subscribe({
        next: (updated) => {
          this.todos.update((items) =>
            items.map((item) => (item.id === updated.id ? updated : item)),
          );
          this.editingId.set(null);
        },
        error: () => {
          this.error.set('Failed to save changes.');
        },
      });
  }

  protected deleteTodo(id: number): void {
    this.error.set(null);
    this.todoService.delete(id).subscribe({
      next: () => {
        this.todos.update((items) => items.filter((item) => item.id !== id));
      },
      error: () => {
        this.error.set('Failed to delete task.');
      },
    });
  }

  protected clearCompleted(): void {
    this.error.set(null);
    this.todoService.clearCompleted().subscribe({
      next: () => {
        this.todos.update((items) => items.filter((item) => !item.isCompleted));
      },
      error: () => {
        this.error.set('Failed to clear completed tasks.');
      },
    });
  }
}
