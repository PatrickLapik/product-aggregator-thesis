'use client';

import * as React from 'react';
import './styles.css';
import SearchBar from '../SearchBar/SearchBar';
import Overlay from '../ui/Overlay/Overlay';
import { SearchIcon } from 'lucide-react';
import Button from '../ui/Button/Button';

interface SearchOverlayProps {
  isOpen: boolean;
  onClose: () => void;
}

const SearchOverlay: React.FunctionComponent<SearchOverlayProps> = ({
  isOpen,
  onClose,
}) => {
  return (
    <Overlay title="Otsing" titleHidden bare isOpen={isOpen} onClose={onClose}>
      <SearchBar onSubmit={onClose} />
    </Overlay>
  );
};

interface SearchTriggerProps {
  onClick: () => void;
  className?: string;
}

const SearchTrigger: React.FunctionComponent<SearchTriggerProps> = ({
  onClick,
  className,
}) => {
  return (
    <React.Fragment>
      <button
        className={`search-trigger not-show-mobile ${className ?? ''}`}
        onClick={onClick}
        aria-label="Open search"
      >
        <SearchIcon size={16} className="search-trigger__icon" />
        <span className="search-trigger__text">Otsi tooteid...</span>
        <kbd className="search-trigger__kbd">Ctrl+K</kbd>
      </button>
      <Button
        className="not-show-desktop"
        theme="icon"
        onClick={onClick}
        leftIcon={SearchIcon}
      />
    </React.Fragment>
  );
};

export { SearchOverlay, SearchTrigger };
