interface LoadingSkeletonProps {
  rows?: number;
  type?: 'table' | 'card' | 'form' | 'list';
}

export default function LoadingSkeleton({ rows = 5, type = 'table' }: LoadingSkeletonProps) {
  if (type === 'card') {
    return (
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {Array.from({ length: rows }).map((_, i) => (
          <div key={i} className="card animate-pulse">
            <div className="h-4 w-1/3 rounded bg-gray-200" />
            <div className="mt-4 h-8 w-2/3 rounded bg-gray-200" />
            <div className="mt-3 h-3 w-1/2 rounded bg-gray-200" />
          </div>
        ))}
      </div>
    );
  }

  if (type === 'form') {
    return (
      <div className="card animate-pulse space-y-6">
        {Array.from({ length: rows }).map((_, i) => (
          <div key={i}>
            <div className="mb-2 h-3 w-1/4 rounded bg-gray-200" />
            <div className="h-10 w-full rounded bg-gray-200" />
          </div>
        ))}
        <div className="h-10 w-32 rounded bg-gray-200" />
      </div>
    );
  }

  if (type === 'list') {
    return (
      <div className="space-y-3">
        {Array.from({ length: rows }).map((_, i) => (
          <div key={i} className="card animate-pulse flex items-center gap-4">
            <div className="h-10 w-10 rounded-full bg-gray-200" />
            <div className="flex-1 space-y-2">
              <div className="h-4 w-1/3 rounded bg-gray-200" />
              <div className="h-3 w-2/3 rounded bg-gray-200" />
            </div>
          </div>
        ))}
      </div>
    );
  }

  return (
    <div className="card animate-pulse">
      <div className="mb-4 flex gap-4">
        {Array.from({ length: 4 }).map((_, i) => (
          <div key={i} className="h-4 flex-1 rounded bg-gray-200" />
        ))}
      </div>
      {Array.from({ length: rows }).map((_, i) => (
        <div key={i} className="mb-3 flex gap-4">
          {Array.from({ length: 4 }).map((_, j) => (
            <div key={j} className="h-3 flex-1 rounded bg-gray-200" />
          ))}
        </div>
      ))}
    </div>
  );
}
