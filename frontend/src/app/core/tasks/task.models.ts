export interface TaskItem {
  id: string;
  title: string;
  description: string;
  status: string;
  dueDate: string;
  userId: string;
}

export interface SaveTaskRequest {
  title: string;
  description: string;
  status: string;
  dueDate: string;
}