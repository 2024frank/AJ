export interface Memory {
  id: number;
  user: string;
  avatar: string;
  location: string;
  text: string;
  imageUrl: string;
  aiCaption?: string;
  coords?: { x: number; y: number };
  visibility: 'public' | 'private';
}
