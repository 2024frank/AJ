import React, { useState, useEffect } from 'react';
import Header from './components/Header';
import ARView from './components/ARView';
import BottomNav from './components/BottomNav';
import { Memory } from './types';
import { generateSingleAiCaption } from './services/geminiService';

// Mock data now includes visibility and coordinates for AR placement
const initialMemoriesData: Memory[] = [
  { id: 1, user: 'Alex', avatar: 'https://i.pravatar.cc/48?u=1', location: 'Campus Green', text: 'This is where I scored my first goal.', imageUrl: 'https://picsum.photos/seed/goal/600/400', visibility: 'public', coords: { x: 100, y: 200 }, aiCaption: "A moment of victory." },
  { id: 2, user: 'Brenda', avatar: 'https://i.pravatar.cc/48?u=2', location: 'Oak Tree Park', text: 'Met my roommate here for the first time.', imageUrl: 'https://picsum.photos/seed/park/600/400', visibility: 'public', coords: { x: 250, y: 350 }, aiCaption: "Where friendships begin." },
  { id: 3, user: 'You', avatar: 'https://i.pravatar.cc/48?u=0', location: 'My Desk', text: 'My secret thinking spot.', imageUrl: 'https://picsum.photos/seed/desk/600/400', visibility: 'private', coords: { x: 180, y: 450 }, aiCaption: "Quiet moments of clarity." },
];

export type View = 'explore' | 'create';

const App: React.FC = () => {
  const [view, setView] = useState<View>('explore');
  const [memories, setMemories] = useState<Memory[]>(initialMemoriesData);

  const addMemory = async (text: string, coords: { x: number; y: number }, visibility: 'public' | 'private') => {
    const newMemory: Memory = {
      id: Date.now(),
      user: 'You',
      avatar: 'https://i.pravatar.cc/48?u=0',
      location: 'Current View',
      text,
      imageUrl: `https://picsum.photos/seed/${Date.now()}/600/400`,
      coords,
      visibility,
    };

    // Add memory instantly for UI responsiveness
    setMemories(prev => [newMemory, ...prev]);
    setView('explore'); // Switch to explore view to see the new pin

    // Generate caption in the background and update
    const caption = await generateSingleAiCaption(text);
    setMemories(prev => prev.map(m => m.id === newMemory.id ? { ...m, aiCaption: caption } : m));
  };

  // Determine which memories to show based on the current view
  const memoriesForView = view === 'explore'
    ? memories.filter(m => m.visibility === 'public' || m.user === 'You') // Show public memories and your own
    : []; // In create mode, don't show any pins for a clean slate

  return (
    <div className="h-full w-full bg-gray-900 text-white flex flex-col font-sans">
      <Header />
      <main className="flex-grow overflow-hidden relative">
        <ARView
          key={view} // Force re-mount on view change to reset states if needed
          mode={view}
          memories={memoriesForView}
          addMemory={addMemory}
        />
      </main>
      <BottomNav activeView={view} setView={setView} />
    </div>
  );
};

export default App;