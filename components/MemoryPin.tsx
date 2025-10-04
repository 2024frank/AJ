import React from 'react';
import { Memory } from '../types';

interface MemoryPinProps {
  memory: Memory;
}

const MemoryPin: React.FC<MemoryPinProps> = ({ memory }) => {
  const isPublic = memory.visibility === 'public';

  const borderColor = isPublic ? 'border-indigo-500' : 'border-gray-500';
  const iconBgColor = isPublic ? 'bg-indigo-600' : 'bg-gray-600';

  const visibilityIcon = isPublic ? (
    // Globe Icon
    <svg xmlns="http://www.w3.org/2000/svg" className="h-4 w-4 text-white" viewBox="0 0 20 20" fill="currentColor">
      <path d="M10 2a8 8 0 100 16 8 8 0 000-16zM2 10a8 8 0 1116 0 8 8 0 01-16 0z" />
      <path d="M12.86 5.14a6 6 0 00-5.72 0 1 1 0 01-.7-1.28A8.01 8.01 0 0110 2a8.01 8.01 0 013.58 1.86 1 1 0 01-.7 1.28zM3.42 7.86a1 1 0 011.28-.7A6.002 6.002 0 0010 6c1.4 0 2.7.48 3.72 1.28a1 1 0 11-.7 1.28A4 4 0 0010 8a4 4 0 00-2.3.72 1 1 0 01-1.28-.7zM10 18a6 6 0 005.72-4.28 1 1 0 111.28.7A8.01 8.01 0 0110 18a8.01 8.01 0 01-7-3.58 1 1 0 111.28-.7A6.002 6.002 0 0010 18z" />
    </svg>
  ) : (
    // Lock Icon
    <svg xmlns="http://www.w3.org/2000/svg" className="h-4 w-4 text-white" viewBox="0 0 20 20" fill="currentColor">
      <path fillRule="evenodd" d="M10 1a4.5 4.5 0 00-4.5 4.5V9H5a2 2 0 00-2 2v6a2 2 0 002 2h10a2 2 0 002-2v-6a2 2 0 00-2-2h-.5V5.5A4.5 4.5 0 0010 1zm3 8V5.5a3 3 0 10-6 0V9h6z" clipRule="evenodd" />
    </svg>
  );

  return (
    <div className="relative group animate-float" style={{ animationDelay: `${memory.id % 10 * 0.2}s` }}>
        <div className={`relative w-16 h-16 rounded-full border-4 ${borderColor} shadow-2xl transition-transform duration-300 group-hover:scale-110`}>
            <img
                src={memory.imageUrl}
                alt={memory.text}
                className="w-full h-full object-cover rounded-full"
            />
            <div className={`absolute -bottom-1 -right-1 w-6 h-6 rounded-full ${iconBgColor} flex items-center justify-center border-2 border-gray-900`}>
                {visibilityIcon}
            </div>
        </div>
        <div className="absolute top-full left-1/2 -translate-x-1/2 mt-2 w-max bg-gray-900/80 text-white text-xs font-bold px-3 py-1.5 rounded-lg opacity-0 group-hover:opacity-100 transition-opacity duration-300 pointer-events-none whitespace-nowrap">
            {memory.user}'s Memory
        </div>
    </div>
  );
};

export default MemoryPin;