
import React from 'react';

const CTA: React.FC = () => {
  return (
    <section id="download" className="py-20 bg-indigo-700">
      <div className="container mx-auto px-6 text-center">
        <h2 className="text-3xl md:text-4xl font-bold text-white">Ready to Create Your Own Memory Map?</h2>
        <p className="mt-4 text-lg text-indigo-200 max-w-2xl mx-auto">
          Download the AR Memory Journal today and start pinning your stories to the world around you.
        </p>
        <div className="mt-8 flex flex-col sm:flex-row justify-center items-center gap-4">
          <a href="#" className="bg-white text-indigo-600 font-semibold py-3 px-8 rounded-lg text-lg hover:bg-gray-200 transition-transform duration-300 transform hover:scale-105 w-full sm:w-auto">
            Download on the App Store
          </a>
          <a href="#" className="border-2 border-white text-white font-semibold py-3 px-8 rounded-lg text-lg hover:bg-white hover:text-indigo-600 transition-colors duration-300 w-full sm:w-auto">
            Get it on Google Play
          </a>
        </div>
      </div>
    </section>
  );
};

export default CTA;
