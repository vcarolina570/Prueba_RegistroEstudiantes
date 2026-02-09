import { instructor } from './instructor';

export interface Course {
  id: string;
  name: string;
  credits: number;
  instructor: instructor;
}