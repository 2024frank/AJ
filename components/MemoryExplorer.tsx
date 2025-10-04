import React from 'react';
import { Memory } from '../types';
import MemoryCard from './MemoryCard';

interface MemoryExplorerProps {
  memories: Memory[];
  isLoading: boolean;
}

const MemoryExplorer: React.FC<MemoryExplorerProps> = ({ memories, isLoading }) => {
  if (isLoading) {
    return (
      <div className="flex items-center justify-center h-full text-gray-400">
        <p>Loading memories...</p>
      </div>
    );
  }

  if (memories.length === 0) {
    return (
      <div className="flex items-center justify-center h-full text-center p-8 text-gray-400">
        <p>No memories yet. Tap 'Create' to add your first one!</p>
      </div>
    );
  }

  return (
    <div className="p-4 space-y-4">
      {memories.map((memory) => (
        <MemoryCard key={memory.id} memory={memory} />
      ))}
    </div>
  );
};

export default MemoryExplorer;
