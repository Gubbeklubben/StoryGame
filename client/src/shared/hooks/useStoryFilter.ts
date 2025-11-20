import { useMemo, useState } from 'react';
import type { StoryMinimalDto } from '@/api';

export const useStoryFilter = (stories: StoryMinimalDto[]) => {
  const [searchQuery, setSearchQuery] = useState('');

  const filteredStories = useMemo(() => {
    if (!searchQuery.trim()) {
      return stories;
    }
    
    const query = searchQuery.toLowerCase();
    return stories.filter(story => 
      story.title.toLowerCase().includes(query) || 
      (story.description && story.description.toLowerCase().includes(query))
    );
  }, [stories, searchQuery]);

  return {
    searchQuery,
    setSearchQuery,
    filteredStories
  };
};