import { NextRequest } from 'next/server';

const BACKEND_URL = process.env.BACKEND_URL ?? 'http://localhost:5001';

export async function POST(req: NextRequest) {
  const apiKey = req.headers.get('X-AI-ApiKey') ?? '';
  const provider = req.headers.get('X-AI-Provider') ?? 'gemini';

  const formData = await req.formData();

  const backendRes = await fetch(`${BACKEND_URL}/api/documents/upload`, {
    method: 'POST',
    headers: {
      'X-AI-ApiKey': apiKey,
      'X-AI-Provider': provider,
    },
    body: formData,
  });

  const data = await backendRes.json();
  return Response.json(data, { status: backendRes.status });
}
