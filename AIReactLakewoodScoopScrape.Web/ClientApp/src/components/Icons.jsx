const paths = {
  paper: <><path d="M5 4h12v16H5z"/><path d="M17 8h3v10a2 2 0 0 1-2 2h-1M8 8h6M8 12h6M8 16h6"/></>,
  external: <><path d="M13 5h6v6M19 5l-9 9"/><path d="M10 5H6a1 1 0 0 0-1 1v12a1 1 0 0 0 1 1h12a1 1 0 0 0 1-1v-4"/></>,
  comments: <path d="M20 11.5a7.5 7.5 0 0 1-7.5 7.5H5l1.5-3A7.5 7.5 0 1 1 20 11.5Z"/>,
  refresh: <><path d="M19 8a8 8 0 0 0-14 1M5 5v4h4M5 16a8 8 0 0 0 14-1M19 19v-4h-4"/></>,
  search: <><circle cx="10.5" cy="10.5" r="6.5"/><path d="m16 16 4 4"/></>,
  image: <><rect x="3" y="4" width="18" height="16" rx="2"/><circle cx="8" cy="9" r="1.5"/><path d="m4 17 5-5 4 4 3-3 5 5"/></>,
};

export default function Icon({ name, size = 20 }) {
  return <svg width={size} height={size} viewBox="0 0 24 24" fill="none"
    stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round"
    aria-hidden="true">{paths[name]}</svg>;
}
