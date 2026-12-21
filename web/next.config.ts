import type { NextConfig } from "next";

// GitHub Pages project sites are served below /<repository-name>.
// Local development and Vercel keep the root path.
const isGitHubPages = process.env.GITHUB_PAGES === "true";

const nextConfig: NextConfig = {
  output: "export",
  ...(isGitHubPages ? { basePath: "/NEXUS-Remote" } : {}),
  trailingSlash: true,
  images: { unoptimized: true }
};

export default nextConfig;
