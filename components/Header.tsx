import React from 'react';

const Header: React.FC = () => {
  return (
    <header className="flex-shrink-0 bg-gray-800 border-b border-gray-700 z-10">
      <div className="container mx-auto px-4 py-3 flex items-center justify-center text-center">
        <div className="flex items-center space-x-2">
          <svg className="w-6 h-6 text-indigo-500" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z"></path><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M15 11a3 3 0 11-6 0 3 3 0 016 0z"></path></svg>
          <h1 className="text-lg font-bold text-white">AR Memory Journal</h1>
        </div>
      </div>
    </header>
  );
};

export default Header;
