import React, { useState, useEffect, useRef } from 'react';
import { Memory } from '../types';

interface CreateViewProps {
  addMemory: (text: string, coords: { x: number; y: number }) => void;
  memories: Memory[];
}

const CreateView: React.FC<CreateViewProps> = ({ addMemory, memories }) => {
  const [showModal, setShowModal] = useState(false);
  const [memoryText, setMemoryText] = useState('');
  const [tapCoords, setTapCoords] = useState<{ x: number; y: number } | null>(null);
  const videoRef = useRef<HTMLVideoElement>(null);
  const streamRef = useRef<MediaStream | null>(null);
  const [cameraError, setCameraError] = useState<string | null>(null);

  useEffect(() => {
    const enableCamera = async () => {
      try {
        const stream = await navigator.mediaDevices.getUserMedia({ 
          video: { facingMode: 'environment' } // Prefer rear camera for AR feel
        });
        if (videoRef.current) {
          videoRef.current.srcObject = stream;
        }
        streamRef.current = stream;
        setCameraError(null);
      } catch (err) {
        console.error("Error accessing camera:", err);
        setCameraError("Camera access denied. Please allow camera permissions in your browser settings to use this feature.");
      }
    };

    enableCamera();

    // Cleanup function to stop the camera stream when the component unmounts
    return () => {
      if (streamRef.current) {
        streamRef.current.getTracks().forEach(track => track.stop());
      }
    };
  }, []); // Empty dependency array ensures this runs only once on mount

  const handleTap = (e: React.MouseEvent<HTMLDivElement>) => {
    if (showModal || cameraError) return;
    const rect = e.currentTarget.getBoundingClientRect();
    const x = e.clientX - rect.left;
    const y = e.clientY - rect.top;
    setTapCoords({ x, y });
    setShowModal(true);
  };

  const handleSave = () => {
    if (memoryText.trim() && tapCoords) {
      addMemory(memoryText, tapCoords);
      setMemoryText('');
      setShowModal(false);
      setTapCoords(null);
    }
  };

  const handleCloseModal = () => {
    setShowModal(false);
    setMemoryText('');
    setTapCoords(null);
  };
  
  return (
    <div className="h-full w-full relative bg-black cursor-pointer" onClick={handleTap}>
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
          
          {!showModal && (
            <div className="absolute inset-0 flex items-center justify-center p-8 text-center pointer-events-none">
              <p className="text-white text-2xl font-bold bg-black/50 p-4 rounded-lg animate-pulse">Tap anywhere to place a memory</p>
            </div>
          )}

          {memories.filter(m => m.coords).map(m => (
            <div key={m.id} className="absolute -translate-x-1/2 -translate-y-1/2 text-indigo-400" style={{ left: m.coords!.x, top: m.coords!.y }}>
              <svg className="w-8 h-8 drop-shadow-lg animate-bounce" style={{ animationDuration: '2s' }} fill="currentColor" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg"><path fillRule="evenodd" d="M5.05 4.05a7 7 0 119.9 9.9L10 20l-4.95-5.95a7 7 0 010-9.9zM10 11a2 2 0 100-4 2 2 0 000 4z" clipRule="evenodd"></path></svg>
            </div>
          ))}

          {showModal && (
            <div className="absolute inset-0 bg-black/70 flex items-center justify-center p-4" onClick={(e) => e.stopPropagation()}>
              <div className="bg-gray-800 rounded-lg p-6 w-full max-w-sm border border-gray-700 shadow-xl" onClick={(e) => e.stopPropagation()}>
                <h3 className="text-lg font-bold mb-4 text-white">Add a Memory</h3>
                <textarea
                  className="w-full bg-gray-700 text-white rounded-md p-2 h-28 resize-none focus:ring-2 focus:ring-indigo-500 focus:outline-none"
                  placeholder="What happened here?"
                  value={memoryText}
                  onChange={(e) => setMemoryText(e.target.value)}
                  autoFocus
                ></textarea>
                <div className="flex justify-end space-x-3 mt-4">
                  <button onClick={handleCloseModal} className="px-4 py-2 rounded-md bg-gray-600 hover:bg-gray-500 transition-colors font-semibold">Cancel</button>
                  <button onClick={handleSave} className="px-4 py-2 rounded-md bg-indigo-600 hover:bg-indigo-500 transition-colors font-semibold">Save</button>
                </div>
              </div>
            </div>
          )}
        </>
      )}
    </div>
  );
};

export default CreateView;