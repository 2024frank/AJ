
import React from 'react';

const Hero: React.FC = () => {
  return (
    <section className="relative pt-32 pb-20 text-center bg-gray-900">
      <div className="absolute inset-0 bg-grid-gray-700/20 [mask-image:linear-gradient(to_bottom,white_10%,transparent_100%)]"></div>
      <div className="container mx-auto px-6 relative z-10">
        <h2 className="text-4xl md:text-6xl font-extrabold text-white leading-tight">
          Pin Your Memories in <span className="text-indigo-400">Augmented Reality</span>
        </h2>
        <p className="mt-6 text-lg md:text-xl text-gray-300 max-w-3xl mx-auto">
          Turn the world into your personal journal. Place notes, photos, and AI-powered memories in real-world locations for you and others to discover.
        </p>
        <div className="mt-10 flex flex-col sm:flex-row justify-center items-center gap-4">
          <a href="#download" className="bg-indigo-600 text-white font-semibold py-3 px-8 rounded-lg text-lg hover:bg-indigo-500 transition-transform duration-300 transform hover:scale-105 w-full sm:w-auto">
            Download for iOS
          </a>
          <a href="#download" className="bg-gray-700 text-white font-semibold py-3 px-8 rounded-lg text-lg hover:bg-gray-600 transition-transform duration-300 transform hover:scale-105 w-full sm:w-auto">
            Download for Android
          </a>
        </div>
      </div>
    </section>
  );
};

export default Hero;
