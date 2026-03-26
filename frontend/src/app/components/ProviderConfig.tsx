'use client';
import { useState } from 'react';
import { Key } from 'lucide-react';
import type { ProviderConfig } from '../hooks/useProviderConfig';

interface Props {
  onSave: (config: ProviderConfig) => void;
}

export function ProviderConfigModal({ onSave }: Props) {
  const [apiKey, setApiKey] = useState('');
  const [provider, setProvider] = useState('gemini');

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (apiKey.trim()) onSave({ provider, apiKey: apiKey.trim() });
  };

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
      <div className="bg-white rounded-2xl p-6 w-full max-w-md shadow-xl">
        <div className="flex items-center gap-2 mb-4">
          <Key className="h-5 w-5 text-teal-500" />
          <h2 className="text-lg font-semibold text-gray-800">Configurar Provider de IA</h2>
        </div>
        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="text-sm text-gray-600 mb-1 block">Provider</label>
            <select
              value={provider}
              onChange={(e) => setProvider(e.target.value)}
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-teal-400"
            >
              <option value="gemini">Google Gemini</option>
            </select>
          </div>
          <div>
            <label className="text-sm text-gray-600 mb-1 block">API Key</label>
            <input
              type="password"
              value={apiKey}
              onChange={(e) => setApiKey(e.target.value)}
              placeholder="Cole sua API key aqui..."
              className="w-full rounded-lg border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-teal-400"
            />
          </div>
          <button
            type="submit"
            disabled={!apiKey.trim()}
            className="w-full bg-gradient-to-r from-teal-400 to-cyan-400 text-white rounded-lg py-2 text-sm font-medium disabled:opacity-50 disabled:cursor-not-allowed"
          >
            Salvar e começar
          </button>
        </form>
        <p className="text-xs text-gray-400 mt-3 text-center">
          Sua chave é salva apenas no seu browser. Nunca enviada ao servidor.
        </p>
      </div>
    </div>
  );
}
