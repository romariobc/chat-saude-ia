import { NextRequest } from 'next/server';

const BACKEND_URL = process.env.BACKEND_URL ?? 'http://localhost:5001';

export async function POST(req: NextRequest) {
  const apiKey = req.headers.get('X-AI-ApiKey') ?? '';
  const provider = req.headers.get('X-AI-Provider') ?? 'gemini';
  const body = await req.json();

  const backendRes = await fetch(`${BACKEND_URL}/api/chat`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'X-AI-ApiKey': apiKey,
      'X-AI-Provider': provider,
    },
    body: JSON.stringify(body),
  });

  return new Response(backendRes.body, {
    headers: {
      'Content-Type': 'text/event-stream',
      'Cache-Control': 'no-cache',
    },
  });
}
