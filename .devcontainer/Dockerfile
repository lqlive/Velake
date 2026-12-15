FROM mcr.microsoft.com/devcontainers/dotnet:10.0-noble

USER vscode
ENV PATH="/home/vscode/.cargo/bin:${PATH}"
RUN curl -fsSL https://sh.rustup.rs -o /tmp/rustup-init.sh \
    && sh /tmp/rustup-init.sh -y --no-modify-path --profile minimal \
        --component rustfmt,clippy,rust-analyzer,rust-src \
    && rm /tmp/rustup-init.sh
