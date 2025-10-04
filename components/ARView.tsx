import React, { useState, useEffect, useRef } from 'react';
import { Memory } from '../types';
import { View } from '../App';
import MemoryCard from './MemoryCard';
import MemoryPin from './MemoryPin';

interface ARViewProps {
  mode: View;
  addMemory: (text: string, coords: { x: number; y: number }, visibility: 'public' | 'private') => void;
  memories: Memory[];
}

const ARView: React.FC<ARViewProps> = ({ mode, addMemory, memories }) => {
  const [showAddModal, setShowAddModal] = useState(false);
  const [memoryText, setMemoryText] = useState('');
  const [tapCoords, setTapCoords] = useState<{ x: number; y: number } | null>(null);
  const [newMemoryVisibility, setNewMemoryVisibility] = useState<'public' | 'private'>('public');
  
  const [selectedMemory, setSelectedMemory] = useState<Memory | null>(null);

  const videoRef = useRef<HTMLVideoElement>(null);
  const streamRef = useRef<MediaStream | null>(null);
  const [cameraError, setCameraError] = useState<string | null>(null);

  useEffect(() => {
    const enableCamera = async () => {
      setSelectedMemory(null);
      try {
        const stream = await navigator.mediaDevices.getUserMedia({ 
          video: { facingMode: 'environment' }
        });
        if (videoRef.current) {
          videoRef.current.srcObject = stream;
        }
        streamRef.current = stream;
        setCameraError(null);
      } catch (err) {
        console.error("Error accessing camera:", err);
        setCameraError("Camera access denied. Please allow camera permissions to use this feature.");
      }
    };

    enableCamera();

    return () => {
      if (streamRef.current) {
        streamRef.current.getTracks().forEach(track => track.stop());
      }
    };
  }, [mode]);

  const handleBackgroundTap = (e: React.MouseEvent<HTMLDivElement>) => {
    if (mode !== 'create' || showAddModal || selectedMemory || cameraError) return;
    const rect = e.currentTarget.getBoundingClientRect();
    const x = e.clientX - rect.left;
    const y = e.clientY - rect.top;
    setTapCoords({ x, y });
    setShowAddModal(true);
  };

  const handleSave = () => {
    if (memoryText.trim() && tapCoords) {
      addMemory(memoryText, tapCoords, newMemoryVisibility);
      setMemoryText('');
      setShowAddModal(false);
      setTapCoords(null);
    }
  };

  const handleCloseModal = () => {
    setShowAddModal(false);
    setMemoryText('');
    setTapCoords(null);
  };

  const handlePinTap = (memory: Memory) => {
    if (mode === 'explore') {
      setSelectedMemory(memory);
    }
  };
  
  return (
    <div className="h-full w-full relative bg-black" onClick={handleBackgroundTap}>
      <video
        ref={videoRef}
        autoPlay
        playsInline
        muted
        className="absolute top-0 left-0 w-full h-full object-cover"
      ></video>

      {cameraError ? (
        <div className="absolute inset-0 bg-black/70 flex items-center justify-center p-8 text-center">
          <p className="text-white">{cameraError}</p>
        </div>
      ) : (
        <>
          <div className="absolute inset-0 bg-black/10"></div>
          
          {mode === 'create' && !showAddModal && (
            <div className="absolute inset-0 flex items-center justify-center p-8 text-center pointer-events-none">
              <p className="text-white text-2xl font-bold bg-black/50 p-4 rounded-lg animate-pulse">Tap anywhere to place a memory</p>
            </div>
          )}

          {memories.filter(m => m.coords).map(m => (
            <div
              key={m.id}
              className="absolute -translate-x-1/2 -translate-y-1/2 cursor-pointer"
              style={{ left: m.coords!.x, top: m.coords!.y }}
              onClick={(e) => {
                e.stopPropagation();
                handlePinTap(m);
              }}
            >
              <MemoryPin memory={m} />
            </div>
          ))}

          {showAddModal && (
            <div className="absolute inset-0 bg-black/70 flex items-center justify-center p-4" onClick={(e) => e.stopPropagation()}>
              <div className="bg-gray-800 rounded-lg p-6 w-full max-w-sm border border-gray-700 shadow-xl">
                <h3 className="text-lg font-bold mb-4 text-white">Add a Memory</h3>
                <textarea
                  className="w-full bg-gray-700 text-white rounded-md p-2 h-28 resize-none focus:ring-2 focus:ring-indigo-500 focus:outline-none"
                  placeholder="What happened here?"
                  value={memoryText}
                  onChange={(e) => setMemoryText(e.target.value)}
                  autoFocus
                ></textarea>
                
                <div className="mt-4 flex items-center justify-between">
                  <span className="text-gray-300 font-semibold">Visibility:</span>
                  <div className="flex items-center space-x-2 bg-gray-700 p-1 rounded-full">
                     <button onClick={() => setNewMemoryVisibility('public')} className={`px-3 py-1 text-sm rounded-full transition-colors ${newMemoryVisibility === 'public' ? 'bg-indigo-600 text-white' : 'text-gray-400'}`}>Public</button>
                     <button onClick={() => setNewMemoryVisibility('private')} className={`px-3 py-1 text-sm rounded-full transition-colors ${newMemoryVisibility === 'private' ? 'bg-indigo-600 text-white' : 'text-gray-400'}`}>Private</button>
                  </div>
                </div>

                <div className="flex justify-end space-x-3 mt-6">
                  <button onClick={handleCloseModal} className="px-4 py-2 rounded-md bg-gray-600 hover:bg-gray-500 transition-colors font-semibold">Cancel</button>
                  <button onClick={handleSave} className="px-4 py-2 rounded-md bg-indigo-600 hover:bg-indigo-500 transition-colors font-semibold">Save</button>
                </div>
              </div>
            </div>
          )}

          {selectedMemory && (
             <div className="absolute inset-0 bg-black/70 flex items-center justify-center p-4" onClick={() => setSelectedMemory(null)}>
                <div onClick={(e) => e.stopPropagation()}>
                    <MemoryCard memory={selectedMemory} onClose={() => setSelectedMemory(null)} />
                </div>
            </div>
          )}
        </>
      )}
    </div>
  );
};

export default ARView;