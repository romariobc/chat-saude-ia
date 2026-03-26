'use client';
import { Paperclip, Loader2 } from 'lucide-react';
import { useRef, useState } from 'react';

interface Props {
  sessionId: string;
  apiKey: string;
  provider: string;
  onSuccess: () => void;
}

export function FileUpload({ sessionId, apiKey, provider, onSuccess }: Props) {
  const inputRef = useRef<HTMLInputElement>(null);
  const [uploading, setUploading] = useState(false);

  const handleFile = async (file: File) => {
    setUploading(true);
    try {
      const form = new FormData();
      form.append('file', file);
      form.append('sessionId', sessionId);

      const res = await fetch('/api/documents', {
        method: 'POST',
        headers: {
          'X-AI-ApiKey': apiKey,
          'X-AI-Provider': provider,
        },
        body: form,
      });

      if (res.ok) onSuccess();
    } finally {
      setUploading(false);
    }
  };

  return (
    <>
      <input
        ref={inputRef}
        type="file"
        accept=".pdf,.txt,.docx"
        className="hidden"
        onChange={(e) => {
          const file = e.target.files?.[0];
          if (file) handleFile(file);
        }}
      />
      <button
        type="button"
        onClick={() => inputRef.current?.click()}
        disabled={uploading}
        className="shrink-0 p-2 text-gray-500 hover:text-teal-500 hover:bg-gray-100 rounded-lg transition-colors disabled:opacity-50"
        title="Enviar documento para RAG"
      >
        {uploading ? <Loader2 className="h-5 w-5 animate-spin" /> : <Paperclip className="h-5 w-5" />}
      </button>
    </>
  );
}
