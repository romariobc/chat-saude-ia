import { FileText } from 'lucide-react';

export function RagBadge() {
  return (
    <span className="flex items-center gap-1 text-xs bg-teal-50 text-teal-600 border border-teal-200 rounded-full px-2 py-0.5">
      <FileText className="h-3 w-3" />
      RAG ativo
    </span>
  );
}
