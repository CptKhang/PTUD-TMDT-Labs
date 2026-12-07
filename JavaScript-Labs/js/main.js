/**
 * Portfolio JavaScript Labs - Main Script
 * Cấu hình thông tin tài khoản và repository GitHub của sinh viên.
 */
const GITHUB_CONFIG = {
  username: 'cptkhang',
  repositoryUrl: 'https://github.com/CptKhang/PTUD-TMDT-Labs.git',
  pagesUrl: 'https://cptkhang.github.io/PTUD-TMDT-Labs/JavaScript-Labs/',
};

document.addEventListener('DOMContentLoaded', () => {
  initGitHubProfileLink();
  initAvatarFallback();
  initMobileNavigation();
  initCurrentYear();
});

/**
 * Cập nhật liên kết GitHub cá nhân dựa trên biến GITHUB_CONFIG.username
 */
function initGitHubProfileLink() {
  const githubLink = document.getElementById('github-profile-link');
  const githubLabel = document.getElementById('github-username-label');
  if (!githubLink) return;

  const cleanUsername = GITHUB_CONFIG.username.trim();
  const profileUrl = `https://github.com/${cleanUsername}`;

  githubLink.href = profileUrl;
  if (githubLabel) {
    githubLabel.textContent = `@${cleanUsername}`;
  }
}

/**
 * Hiển thị fallback chữ cái viết tắt nếu file ./assets/avatar.png bị thiếu hoặc lỗi tải
 */
function initAvatarFallback() {
  const avatarWrapper = document.getElementById('avatar-wrapper');
  const avatarImg = document.getElementById('student-avatar');
  if (!avatarWrapper || !avatarImg) return;

  const showFallback = () => {
    avatarWrapper.classList.add('is-fallback');
  };

  avatarImg.addEventListener('error', showFallback);

  if (avatarImg.complete && avatarImg.naturalWidth === 0) {
    showFallback();
  }
}

/**
 * Bật/tắt menu điều hướng trên màn hình điện thoại
 */
function initMobileNavigation() {
  const toggleBtn = document.getElementById('nav-toggle');
  const navMenu = document.getElementById('nav-menu');
  if (!toggleBtn || !navMenu) return;

  toggleBtn.addEventListener('click', () => {
    const isOpen = navMenu.classList.toggle('is-open');
    toggleBtn.setAttribute('aria-expanded', String(isOpen));
  });

  navMenu.querySelectorAll('a').forEach((link) => {
    link.addEventListener('click', () => {
      navMenu.classList.remove('is-open');
      toggleBtn.setAttribute('aria-expanded', 'false');
    });
  });
}

/**
 * Tự động cập nhật năm hiện tại ở footer
 */
function initCurrentYear() {
  const yearEl = document.getElementById('current-year');
  if (yearEl) {
    yearEl.textContent = String(new Date().getFullYear());
  }
}
