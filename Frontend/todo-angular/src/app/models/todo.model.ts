export type TodoPriority = 'low' | 'medium' | 'high';
export type TodoFilter = 'all' | 'active' | 'completed';

export interface TodoItem {
  id: number;
  title: string;
  description: string | null;
  isCompleted: boolean;
  priority: TodoPriority;
  createdAt: string;
}

export interface CreateTodoRequest {
  title: string;
  description?: string;
  priority: TodoPriority;
}

export interface UpdateTodoRequest {
  title?: string;
  description?: string;
  isCompleted?: boolean;
  priority?: TodoPriority;
}
