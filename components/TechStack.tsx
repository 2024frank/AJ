
import React from 'react';

const TechItem: React.FC<{ name: string; category: string }> = ({ name, category }) => (
    <div className="bg-gray-800 border border-gray-700 rounded-lg p-4 text-center">
        <p className="font-bold text-white">{name}</p>
        <p className="text-sm text-indigo-400">{category}</p>
    </div>
);

const TechStack: React.FC = () => {
    return (
        <section className="py-20 bg-gray-900/50">
            <div className="container mx-auto px-6">
                <div className="text-center mb-12">
                    <h2 className="text-3xl md:text-4xl font-bold text-white">Our Technology</h2>
                    <p className="text-lg text-gray-400 mt-2">A modern stack for a next-generation experience.</p>
                </div>
                <div className="max-w-4xl mx-auto">
                    <div className="grid grid-cols-2 md:grid-cols-4 gap-4 md:gap-6">
                        <TechItem name="Unity + AR Foundation" category="Mobile Frontend" />
                        <TechItem name="Node.js / Express" category="Backend Server" />
                        <TechItem name="MySQL / Postgres" category="Database" />
                        <TechItem name="GoDaddy" category="Hosting & Domain" />
                        <TechItem name="Gemini API" category="AI Captions" />
                        <TechItem name="ElevenLabs" category="AI Voice" />
                        <TechItem name="ARCore" category="Android AR" />
                        <TechItem name="ARKit" category="iOS AR" />
                    </div>
                </div>
            </div>
        </section>
    );
};

export default TechStack;
