import React from 'react';
import { Memory } from '../types';

interface MemoryCardProps {
  memory: Memory;
  onClose?: () => void;
}

const MemoryCard: React.FC<MemoryCardProps> = ({ memory, onClose }) => {
  const isLoadingCaption = !memory.aiCaption;

  return (
    <div className="bg-gray-800 rounded-xl overflow-hidden shadow-2xl border border-indigo-500/30 flex flex-col w-full max-w-sm mx-auto transition-transform duration-300 hover:transform hover:-translate-y-1 hover:shadow-indigo-500/40">
       <div className="relative">
        <img className="w-full h-48 object-cover" src={memory.imageUrl} alt={memory.location} />
        {/* FIX: Conditionally render close button only if onClose is provided */}
        {onClose && <button onClick={onClose} className="absolute top-2 right-2 bg-black/50 text-white rounded-full p-1.5 hover:bg-black/80 transition-colors" aria-label="Close memory details">
            <svg xmlns="http://www.w3.org/2000/svg" className="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M6 18L18 6M6 6l12 12" /></svg>
        </button>}
       </div>
      <div className="p-4 flex flex-col flex-grow">
        <div className="flex items-center mb-4">
          <img className="w-10 h-10 rounded-full mr-3 border-2 border-gray-600" src={memory.avatar} alt={memory.user} />
          <div>
            <p className="font-bold text-white">{memory.user}</p>
            <p className="text-sm text-gray-400">{memory.location}</p>
          </div>
        </div>
        <p className="text-gray-300 mb-4 flex-grow">"{memory.text}"</p>
        <div className="mt-auto pt-4 border-t border-gray-700">
          <div className="flex items-center justify-between">
            <div className="flex items-center space-x-2">
               <svg xmlns="http://www.w3.org/2000/svg" className="h-5 w-5 text-indigo-400" viewBox="0 0 20 20" fill="currentColor">
                <path d="M5 4a2 2 0 012-2h6a2 2 0 012 2v1h-1.618a1.5 1.5 0 00-1.448.894L10 8.618l-1.934-2.724A1.5 1.5 0 006.618 5H5V4z" />
                <path fillRule="evenodd" d="M3 10a2 2 0 012-2h10a2 2 0 012 2v5a2 2 0 01-2-2H5a2 2 0 01-2-2v-5zm3 0h8v5H6v-5z" clipRule="evenodd" />
              </svg>
              <h4 className="text-sm font-semibold text-gray-400">Gemini Caption</h4>
            </div>
          </div>
          {isLoadingCaption ? (
            <div className="mt-2 h-5 w-3/4 bg-gray-700 rounded animate-pulse"></div>
          ) : (
            <p className="text-indigo-300 italic mt-2">“{memory.aiCaption}”</p>
          )}
        </div>
      </div>
    </div>
  );
};

export default MemoryCard;