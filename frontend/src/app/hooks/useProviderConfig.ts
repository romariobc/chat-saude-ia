'use client';
import { useState, useEffect } from 'react';

export interface ProviderConfig {
  provider: string;
  apiKey: string;
}

export function useProviderConfig() {
  const [config, setConfig] = useState<ProviderConfig | null>(null);
  const [isLoaded, setIsLoaded] = useState(false);

  useEffect(() => {
    const stored = localStorage.getItem('chatsaude_provider');
    if (stored) {
      try {
        setConfig(JSON.parse(stored));
      } catch {
        localStorage.removeItem('chatsaude_provider');
      }
    }
    setIsLoaded(true);
  }, []);

  const saveConfig = (newConfig: ProviderConfig) => {
    localStorage.setItem('chatsaude_provider', JSON.stringify(newConfig));
    setConfig(newConfig);
  };

  const clearConfig = () => {
    localStorage.removeItem('chatsaude_provider');
    setConfig(null);
  };

  return { config, saveConfig, clearConfig, isLoaded };
}
