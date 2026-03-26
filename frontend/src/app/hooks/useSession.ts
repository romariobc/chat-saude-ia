'use client';
import { useState, useEffect } from 'react';

export function useSession() {
  const [sessionId, setSessionId] = useState<string>('');
  const [hasDocuments, setHasDocuments] = useState(false);

  useEffect(() => {
    let stored = localStorage.getItem('chatsaude_session');
    if (!stored) {
      stored = crypto.randomUUID();
      localStorage.setItem('chatsaude_session', stored);
    }
    setSessionId(stored);
  }, []);

  return { sessionId, hasDocuments, setHasDocuments };
}
