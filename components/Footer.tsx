
import React from 'react';

const Footer: React.FC = () => {
  return (
    <footer className="bg-gray-900 border-t border-gray-800">
      <div className="container mx-auto px-6 py-8 text-center text-gray-400">
        <p>&copy; {new Date().getFullYear()} AR Memory Journal. All rights reserved.</p>
        <p className="text-sm mt-2">Hosted on GoDaddy at <a href="https://mymemorymap.tech" className="text-indigo-400 hover:underline">mymemorymap.tech</a></p>
      </div>
    </footer>
  );
};

export default Footer;
