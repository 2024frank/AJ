import { GoogleGenAI, Type } from "@google/genai";
import { Memory } from '../types';

if (!process.env.API_KEY) {
  console.warn("API_KEY environment variable not set. Using mock responses.");
}

const ai = new GoogleGenAI({ apiKey: process.env.API_KEY! });

const mockCaptions = [
    "Where new chapters began.",
    "Echoes of laughter under the sun.",
    "A moment suspended in time's gentle flow.",
    "The city's heartbeat, captured in a glance.",
    "Quiet reflections by the water's edge.",
    "Adventure's call from a path less traveled.",
];

export const generateAiCaptions = async (memories: Memory[]): Promise<Memory[]> => {
  if (!process.env.API_KEY) {
    return memories.map((memory, index) => ({
      ...memory,
      aiCaption: mockCaptions[index % mockCaptions.length]
    }));
  }

  try {
    const memoryTexts = memories.map(m => ({ id: m.id, text: m.text }));

    const response = await ai.models.generateContent({
      model: "gemini-2.5-flash",
      contents: `Generate a short, creative, and poetic caption for each of these user-submitted memories. The caption should be no more than 6 words. Here are the memories:\n${JSON.stringify(memoryTexts)}`,
      config: {
        responseMimeType: "application/json",
        responseSchema: {
          type: Type.OBJECT,
          properties: {
            captions: {
              type: Type.ARRAY,
              items: {
                type: Type.OBJECT,
                properties: {
                  id: { type: Type.NUMBER },
                  caption: { type: Type.STRING }
                },
                required: ["id", "caption"]
              }
            }
          },
          required: ["captions"]
        }
      }
    });

    const jsonText = response.text.trim();
    const parsedResponse = JSON.parse(jsonText) as { captions: { id: number; caption: string }[] };
    const captionsMap = new Map<number, string>();
    parsedResponse.captions.forEach(item => {
      captionsMap.set(item.id, item.caption);
    });

    return memories.map(memory => ({
      ...memory,
      aiCaption: captionsMap.get(memory.id) || "A memory worth remembering."
    }));
  } catch (error) {
    console.error("Error generating AI captions:", error);
    return memories.map((memory, index) => ({
      ...memory,
      aiCaption: mockCaptions[index % mockCaptions.length]
    }));
  }
};

export const generateSingleAiCaption = async (memoryText: string): Promise<string> => {
  if (!process.env.API_KEY) {
    return mockCaptions[Math.floor(Math.random() * mockCaptions.length)];
  }

  try {
    const response = await ai.models.generateContent({
      model: "gemini-2.5-flash",
      contents: `Generate a short, creative, and poetic caption for this user-submitted memory. The caption should be no more than 6 words. Memory: "${memoryText}"`,
      config: {
        responseMimeType: "application/json",
        responseSchema: {
          type: Type.OBJECT,
          properties: {
            caption: { type: Type.STRING, description: "The poetic caption." }
          },
          required: ["caption"]
        }
      }
    });

    const jsonText = response.text.trim();
    const parsedResponse = JSON.parse(jsonText) as { caption: string };
    return parsedResponse.caption || "A beautiful moment.";
  } catch (error) {
    console.error("Error generating single AI caption:", error);
    return mockCaptions[Math.floor(Math.random() * mockCaptions.length)];
  }
};
